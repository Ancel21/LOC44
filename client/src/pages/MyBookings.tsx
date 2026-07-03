import { useState, useEffect } from 'react';
import { toast } from 'react-hot-toast';
import { Calendar, Clock, CheckCircle, XCircle, AlertCircle } from 'lucide-react';
import { bookingService } from '../services/booking.service';
import { Booking } from '../types';
import { format } from 'date-fns';
import { fr } from 'date-fns/locale';

export default function MyBookings() {
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadBookings();
  }, []);

  const loadBookings = async () => {
    try {
      const data = await bookingService.getMyBookings();
      setBookings(data);
    } catch (error) {
      toast.error('Erreur lors du chargement des réservations');
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = async (id: string) => {
    if (!confirm('Êtes-vous sûr de vouloir annuler cette réservation ?')) return;

    try {
      await bookingService.cancelBooking(id);
      toast.success('Réservation annulée');
      loadBookings();
    } catch (error) {
      toast.error('Erreur lors de l\'annulation');
    }
  };

  const getStatusBadge = (status: string) => {
    const badges: Record<string, { color: string; icon: any; text: string }> = {
      Pending: { color: 'bg-yellow-100 text-yellow-800', icon: Clock, text: 'En attente' },
      Confirmed: { color: 'bg-blue-100 text-blue-800', icon: CheckCircle, text: 'Confirmée' },
      Paid: { color: 'bg-green-100 text-green-800', icon: CheckCircle, text: 'Payée' },
      Rejected: { color: 'bg-red-100 text-red-800', icon: XCircle, text: 'Rejetée' },
      Cancelled: { color: 'bg-gray-100 text-gray-800', icon: XCircle, text: 'Annulée' },
      Completed: { color: 'bg-green-100 text-green-800', icon: CheckCircle, text: 'Terminée' },
    };

    const badge = badges[status] || badges.Pending;
    const Icon = badge.icon;

    return (
      <span className={`inline-flex items-center px-3 py-1 rounded-full text-sm font-medium ${badge.color}`}>
        <Icon className="w-4 h-4 mr-1" />
        {badge.text}
      </span>
    );
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center min-h-[60vh]">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 className="text-4xl font-bold mb-8">Mes Réservations</h1>

      {bookings.length === 0 ? (
        <div className="card text-center py-12">
          <Calendar className="w-16 h-16 text-gray-300 mx-auto mb-4" />
          <p className="text-gray-500 text-lg">Vous n'avez pas encore de réservation</p>
        </div>
      ) : (
        <div className="space-y-4">
          {bookings.map((booking) => (
            <div key={booking.id} className="card hover:shadow-lg transition-shadow">
              <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
                <div className="flex-1">
                  <div className="flex items-center gap-3 mb-2">
                    <h3 className="text-xl font-bold">
                      {booking.carBrand} {booking.carModel}
                    </h3>
                    {getStatusBadge(booking.status)}
                  </div>
                  <div className="text-gray-600 space-y-1">
                    <p>
                      <Calendar className="w-4 h-4 inline mr-1" />
                      {format(new Date(booking.startDate), 'dd MMMM yyyy', { locale: fr })} → {format(new Date(booking.endDate), 'dd MMMM yyyy', { locale: fr })}
                    </p>
                    <p>
                      <strong>Durée:</strong> {booking.totalDays} jour{booking.totalDays > 1 ? 's' : ''}
                    </p>
                    <p>
                      <strong>Immatriculation:</strong> {booking.carLicensePlate}
                    </p>
                  </div>

                  {booking.adminNotes && (
                    <div className="mt-2 p-2 bg-blue-50 rounded">
                      <p className="text-sm text-blue-800">
                        <strong>Note admin:</strong> {booking.adminNotes}
                      </p>
                    </div>
                  )}

                  {booking.rejectionReason && (
                    <div className="mt-2 p-2 bg-red-50 rounded">
                      <p className="text-sm text-red-800">
                        <strong>Raison du rejet:</strong> {booking.rejectionReason}
                      </p>
                    </div>
                  )}
                </div>

                <div className="text-right">
                  <p className="text-2xl font-bold text-primary-600 mb-1">
                    {booking.totalAmount.toFixed(2)} €
                  </p>
                  <p className="text-sm text-gray-500 mb-3">
                    Caution: {booking.depositAmount.toFixed(2)} €
                  </p>

                  {booking.status === 'Pending' && (
                    <button
                      onClick={() => handleCancel(booking.id)}
                      className="text-red-600 hover:text-red-800 text-sm font-medium"
                    >
                      Annuler
                    </button>
                  )}

                  {booking.status === 'Confirmed' && (
                    <div className="bg-green-50 text-green-800 px-3 py-2 rounded text-sm">
                      En attente de paiement
                    </div>
                  )}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
