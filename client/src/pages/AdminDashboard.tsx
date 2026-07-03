import { useState, useEffect } from 'react';
import { toast } from 'react-hot-toast';
import { Users, Car, Calendar, CheckCircle, XCircle, Download } from 'lucide-react';
import { bookingService } from '../services/booking.service';
import { Booking } from '../types';
import { format } from 'date-fns';
import { fr } from 'date-fns/locale';

export default function AdminDashboard() {
  const [activeTab, setActiveTab] = useState<'pending' | 'all'>('pending');
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState<string | null>(null);

  useEffect(() => {
    loadBookings();
  }, [activeTab]);

  const loadBookings = async () => {
    setLoading(true);
    try {
      const data = activeTab === 'pending'
        ? await bookingService.getPendingBookings()
        : await bookingService.getAllBookings();
      setBookings(data);
    } catch (error) {
      toast.error('Erreur lors du chargement');
    } finally {
      setLoading(false);
    }
  };

  const handleConfirm = async (id: string) => {
    const notes = prompt('Notes pour le client (optionnel):');
    if (notes === null) return;

    setActionLoading(id);
    try {
      await bookingService.confirmBooking(id, notes || undefined);
      toast.success('Réservation confirmée');
      loadBookings();
    } catch (error) {
      toast.error('Erreur lors de la confirmation');
    } finally {
      setActionLoading(null);
    }
  };

  const handleReject = async (id: string) => {
    const reason = prompt('Raison du rejet:');
    if (!reason) return;

    setActionLoading(id);
    try {
      await bookingService.rejectBooking(id, reason);
      toast.success('Réservation rejetée');
      loadBookings();
    } catch (error) {
      toast.error('Erreur lors du rejet');
    } finally {
      setActionLoading(null);
    }
  };

  const handleMarkPaid = async (id: string) => {
    const reference = prompt('Référence de paiement:');
    if (!reference) return;

    setActionLoading(id);
    try {
      await bookingService.markAsPaid(id, reference);
      toast.success('Paiement enregistré');
      loadBookings();
    } catch (error) {
      toast.error('Erreur lors de l\'enregistrement');
    } finally {
      setActionLoading(null);
    }
  };

  const downloadMonthlyReport = async () => {
    const now = new Date();
    const year = now.getFullYear();
    const month = now.getMonth() + 1;

    try {
      const response = await fetch(`/api/reports/monthly/${year}/${month}`, {
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('token')}`
        }
      });

      if (!response.ok) throw new Error();

      const blob = await response.blob();
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `Rapport_${month}_${year}.xlsx`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);

      toast.success('Rapport téléchargé');
    } catch (error) {
      toast.error('Erreur lors du téléchargement');
    }
  };

  const getStatusBadge = (status: string) => {
    const colors: Record<string, string> = {
      Pending: 'bg-yellow-100 text-yellow-800',
      Confirmed: 'bg-blue-100 text-blue-800',
      Paid: 'bg-green-100 text-green-800',
      Rejected: 'bg-red-100 text-red-800',
      Cancelled: 'bg-gray-100 text-gray-800',
      Completed: 'bg-green-100 text-green-800',
    };
    return colors[status] || colors.Pending;
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <div className="flex justify-between items-center mb-8">
        <h1 className="text-4xl font-bold">Administration</h1>
        <button onClick={downloadMonthlyReport} className="btn-primary flex items-center">
          <Download className="w-4 h-4 mr-2" />
          Télécharger rapport mensuel
        </button>
      </div>

      {/* Tabs */}
      <div className="mb-6 border-b border-gray-200">
        <div className="flex space-x-8">
          <button
            onClick={() => setActiveTab('pending')}
            className={`pb-4 px-1 border-b-2 font-medium text-sm ${
              activeTab === 'pending'
                ? 'border-primary-600 text-primary-600'
                : 'border-transparent text-gray-500 hover:text-gray-700'
            }`}
          >
            Demandes en attente
          </button>
          <button
            onClick={() => setActiveTab('all')}
            className={`pb-4 px-1 border-b-2 font-medium text-sm ${
              activeTab === 'all'
                ? 'border-primary-600 text-primary-600'
                : 'border-transparent text-gray-500 hover:text-gray-700'
            }`}
          >
            Toutes les réservations
          </button>
        </div>
      </div>

      {loading ? (
        <div className="flex justify-center items-center min-h-[40vh]">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
        </div>
      ) : bookings.length === 0 ? (
        <div className="card text-center py-12">
          <Calendar className="w-16 h-16 text-gray-300 mx-auto mb-4" />
          <p className="text-gray-500 text-lg">Aucune réservation</p>
        </div>
      ) : (
        <div className="space-y-4">
          {bookings.map((booking) => (
            <div key={booking.id} className="card">
              <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
                {/* Client Info */}
                <div>
                  <h3 className="font-semibold text-gray-900 mb-2 flex items-center">
                    <Users className="w-4 h-4 mr-1" />
                    Client
                  </h3>
                  <p className="text-sm"><strong>{booking.userName}</strong></p>
                  <p className="text-sm text-gray-600">{booking.userEmail}</p>
                  <p className="text-sm text-gray-600">{booking.userPhone}</p>
                </div>

                {/* Booking Info */}
                <div>
                  <h3 className="font-semibold text-gray-900 mb-2 flex items-center">
                    <Car className="w-4 h-4 mr-1" />
                    Véhicule
                  </h3>
                  <p className="text-sm">
                    <strong>{booking.carBrand} {booking.carModel}</strong>
                  </p>
                  <p className="text-sm text-gray-600">{booking.carLicensePlate}</p>
                  <p className="text-sm text-gray-600 mt-2">
                    {format(new Date(booking.startDate), 'dd/MM/yyyy', { locale: fr })} → {format(new Date(booking.endDate), 'dd/MM/yyyy', { locale: fr })}
                  </p>
                  <p className="text-sm text-gray-600">
                    {booking.totalDays} jour{booking.totalDays > 1 ? 's' : ''} • {booking.totalAmount.toFixed(2)} €
                  </p>
                  {booking.customerNotes && (
                    <p className="text-sm text-gray-500 mt-2 italic">
                      Note: {booking.customerNotes}
                    </p>
                  )}
                </div>

                {/* Status & Actions */}
                <div className="flex flex-col justify-between">
                  <div>
                    <span className={`inline-block px-3 py-1 rounded-full text-sm font-medium ${getStatusBadge(booking.status)}`}>
                      {booking.status}
                    </span>
                    <p className="text-xs text-gray-500 mt-2">
                      Créée: {format(new Date(booking.createdAt), 'dd/MM/yyyy HH:mm', { locale: fr })}
                    </p>
                  </div>

                  {booking.status === 'Pending' && (
                    <div className="flex gap-2 mt-4">
                      <button
                        onClick={() => handleConfirm(booking.id)}
                        disabled={actionLoading === booking.id}
                        className="flex-1 bg-green-600 text-white px-3 py-2 rounded hover:bg-green-700 disabled:opacity-50 flex items-center justify-center text-sm"
                      >
                        <CheckCircle className="w-4 h-4 mr-1" />
                        Confirmer
                      </button>
                      <button
                        onClick={() => handleReject(booking.id)}
                        disabled={actionLoading === booking.id}
                        className="flex-1 bg-red-600 text-white px-3 py-2 rounded hover:bg-red-700 disabled:opacity-50 flex items-center justify-center text-sm"
                      >
                        <XCircle className="w-4 h-4 mr-1" />
                        Rejeter
                      </button>
                    </div>
                  )}

                  {booking.status === 'Confirmed' && (
                    <button
                      onClick={() => handleMarkPaid(booking.id)}
                      disabled={actionLoading === booking.id}
                      className="mt-4 bg-primary-600 text-white px-4 py-2 rounded hover:bg-primary-700 disabled:opacity-50 text-sm"
                    >
                      Marquer comme payé
                    </button>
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
