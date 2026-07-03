import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { Search, Calendar } from 'lucide-react';
import { carService } from '../services/car.service';
import { Car, SearchCarsDto } from '../types';
import { format } from 'date-fns';

export default function Cars() {
  const [cars, setCars] = useState<Car[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchParams, setSearchParams] = useState<SearchCarsDto>({});

  useEffect(() => {
    loadCars();
  }, []);

  const loadCars = async () => {
    try {
      const data = await carService.getAllCars();
      setCars(data);
    } catch (error: any) {
      toast.error('Erreur lors du chargement des voitures');
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const data = await carService.searchCars(searchParams);
      setCars(data);
    } catch (error) {
      toast.error('Erreur lors de la recherche');
    } finally {
      setLoading(false);
    }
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
      <h1 className="text-4xl font-bold mb-8">Nos Véhicules</h1>

      {/* Search Form */}
      <div className="card mb-8">
        <h2 className="text-xl font-semibold mb-4 flex items-center">
          <Search className="w-5 h-5 mr-2" />
          Rechercher un véhicule
        </h2>
        <form onSubmit={handleSearch} className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Date de début
            </label>
            <input
              type="date"
              className="input-field"
              onChange={(e) => setSearchParams({ ...searchParams, startDate: e.target.value })}
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Date de fin
            </label>
            <input
              type="date"
              className="input-field"
              onChange={(e) => setSearchParams({ ...searchParams, endDate: e.target.value })}
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Transmission
            </label>
            <select
              className="input-field"
              onChange={(e) => setSearchParams({ ...searchParams, transmission: e.target.value || undefined })}
            >
              <option value="">Tous</option>
              <option value="Manual">Manuelle</option>
              <option value="Automatic">Automatique</option>
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Prix max/jour
            </label>
            <input
              type="number"
              className="input-field"
              placeholder="€"
              onChange={(e) => setSearchParams({ ...searchParams, maxDailyRate: e.target.value ? Number(e.target.value) : undefined })}
            />
          </div>
          <div className="lg:col-span-4">
            <button type="submit" className="btn-primary w-full md:w-auto">
              <Search className="w-4 h-4 inline mr-2" />
              Rechercher
            </button>
            <button
              type="button"
              onClick={() => {
                setSearchParams({});
                loadCars();
              }}
              className="btn-secondary ml-2"
            >
              Réinitialiser
            </button>
          </div>
        </form>
      </div>

      {/* Cars Grid */}
      {cars.length === 0 ? (
        <div className="text-center py-12">
          <p className="text-gray-500 text-lg">Aucun véhicule disponible pour ces critères</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {cars.map((car) => (
            <Link key={car.id} to={`/cars/${car.id}`} className="card hover:shadow-xl transition-shadow">
              <div className="h-48 bg-gray-200 rounded-lg mb-4 overflow-hidden">
                {car.imageUrl ? (
                  <img src={car.imageUrl} alt={`${car.brand} ${car.model}`} className="w-full h-full object-cover" />
                ) : (
                  <div className="w-full h-full flex items-center justify-center text-gray-400">
                    <Calendar className="w-16 h-16" />
                  </div>
                )}
              </div>
              <h3 className="text-xl font-bold mb-2">
                {car.brand} {car.model}
              </h3>
              <p className="text-gray-600 mb-2">{car.year} • {car.transmission === 'Automatic' ? 'Automatique' : 'Manuelle'}</p>
              <div className="flex justify-between items-center">
                <span className="text-2xl font-bold text-primary-600">
                  {car.dailyRate.toFixed(2)} €/jour
                </span>
                <span className="text-sm text-gray-500">
                  {car.seats} places
                </span>
              </div>
              <p className="text-xs text-gray-500 mt-2">{car.location}</p>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
