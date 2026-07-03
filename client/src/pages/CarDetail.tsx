import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { Calendar, Users, Fuel, Settings, MapPin, ChevronLeft } from 'lucide-react';
import { carService } from '../services/car.service';
import { bookingService } from '../services/booking.service';
import { useAuthStore } from '../store/authStore';
import { Car, CreateBookingDto } from '../types';
import { format, differenceInDays } from 'date-fns';

export default function CarDetail() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuthStore();
  const [car, setCar] = useState<Car | null>(null);
  const [loading, setLoading] = useState(true);
  const [booking, setBooking] = useState<CreateBookingDto>({
    carId: id!,
    startDate: '',
    endDate: '',
    customerNotes: '',
  });
  const [totalAmount, setTotalAmount] = useState(0);

  useEffect(() => {
    loadCar();
  }, [id]);

  useEffect(() => {
    if (booking.startDate && booking.endDate && car) {
      const days = differenceInDays(new Date(booking.endDate), new Date(booking.startDate));
      if (days > 0) {
        setTotalAmount(days * car.dailyRate);
      }
    }
  }, [booking.startDate, booking.endDate, car]);

  const loadCar = async () => {
    try {
      const data = await carService.getCarById(id!);
      setCar(data);
    } catch (error) {
      toast.error('Erreur lors du chargement du véhicule');
      navigate('/cars');
    } finally {
      setLoading(false);
    }
  };

  const handleBooking = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!isAuthenticated) {
      toast.error('Veuillez vous connecter pour réserver');
      navigate('/login');
      return;
    }

    if (new Date(booking.startDate) >= new Date(booking.endDate)) {
      toast.error('La date de fin doit être après la date de début');
      return;
    }

    try {
      await bookingService.createBooking(booking);
      toast.success('Demande de réservation envoyée ! Nous vous contacterons bientôt.');
      navigate('/my-bookings');
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Erreur lors de la réservation');
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center min-h-[60vh]">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  if (!car) return null;

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <button
        onClick={() => navigate('/cars')}
        className="flex items-center text-gray-600 hover:text-gray-900 mb-6"
      >
        <ChevronLeft className="w-5 h-5 mr-1" />
        Retour aux véhicules
      </button>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        {/* Car Image */}
        <div>
          <div className="h-96 bg-gray-200 rounded-xl overflow-hidden">
            {car.imageUrl ? (
              <img src={car.imageUrl} alt={`${car.brand} ${car.model}`} className="w-full h-full object-cover" />
            ) : (
              <div className="w-full h-full flex items-center justify-center text-gray-400">
                <Calendar className="w-32 h-32" />
              </div>
            )}
          </div>

          <div className="mt-6 grid grid-cols-2 gap-4">
            <div className="card">
              <Users className="w-6 h-6 text-primary-600 mb-2" />
              <p className="text-sm text-gray-600">Places</p>
              <p className="text-xl font-bold">{car.seats}</p>
            </div>
            <div className="card">
              <Settings className="w-6 h-6 text-primary-600 mb-2" />
              <p className="text-sm text-gray-600">Transmission</p>
              <p className="text-xl font-bold">{car.transmission === 'Automatic' ? 'Auto' : 'Manuel'}</p>
            </div>
            <div className="card">
              <Fuel className="w-6 h-6 text-primary-600 mb-2" />
              <p className="text-sm text-gray-600">Carburant</p>
              <p className="text-xl font-bold">{car.fuelType}</p>
            </div>
            <div className="card">
              <MapPin className="w-6 h-6 text-primary-600 mb-2" />
              <p className="text-sm text-gray-600">Localisation</p>
              <p className="text-sm font-bold">{car.location}</p>
            </div>
          </div>
        </div>

        {/* Car Details & Booking */}
        <div>
          <h1 className="text-4xl font-bold mb-2">
            {car.brand} {car.model}
          </h1>
          <p className="text-xl text-gray-600 mb-4">{car.year} • {car.color}</p>
          <p className="text-3xl font-bold text-primary-600 mb-6">
            {car.dailyRate.toFixed(2)} € / jour
          </p>

          <div className="mb-6">
            <h3 className="text-lg font-semibold mb-2">Description</h3>
            <p className="text-gray-600">{car.description}</p>
          </div>

          {car.features.length > 0 && (
            <div className="mb-6">
              <h3 className="text-lg font-semibold mb-2">Équipements</h3>
              <div className="flex flex-wrap gap-2">
                {car.features.map((feature, index) => (
                  <span key={index} className="bg-primary-100 text-primary-800 px-3 py-1 rounded-full text-sm">
                    {feature}
                  </span>
                ))}
              </div>
            </div>
          )}

          {/* Booking Form */}
          <div className="card bg-gray-50">
            <h3 className="text-xl font-bold mb-4">Réserver ce véhicule</h3>
            <form onSubmit={handleBooking} className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Date de début *
                </label>
                <input
                  type="date"
                  required
                  min={format(new Date(), 'yyyy-MM-dd')}
                  className="input-field"
                  value={booking.startDate}
                  onChange={(e) => setBooking({ ...booking, startDate: e.target.value })}
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Date de fin *
                </label>
                <input
                  type="date"
                  required
                  min={booking.startDate || format(new Date(), 'yyyy-MM-dd')}
                  className="input-field"
                  value={booking.endDate}
                  onChange={(e) => setBooking({ ...booking, endDate: e.target.value })}
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Notes (optionnel)
                </label>
                <textarea
                  className="input-field"
                  rows={3}
                  placeholder="Informations complémentaires..."
                  value={booking.customerNotes}
                  onChange={(e) => setBooking({ ...booking, customerNotes: e.target.value })}
                />
              </div>

              {totalAmount > 0 && (
                <div className="bg-white p-4 rounded-lg">
                  <div className="flex justify-between items-center mb-2">
                    <span className="text-gray-600">Total location</span>
                    <span className="text-xl font-bold">{totalAmount.toFixed(2)} €</span>
                  </div>
                  <div className="flex justify-between items-center">
                    <span className="text-gray-600">Caution</span>
                    <span className="text-lg font-semibold">{car.depositAmount.toFixed(2)} €</span>
                  </div>
                </div>
              )}

              <button type="submit" className="btn-primary w-full">
                Demander une réservation
              </button>
              <p className="text-xs text-gray-500 text-center">
                Votre demande sera vérifiée avant confirmation
              </p>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}
