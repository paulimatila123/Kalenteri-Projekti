using Kalenteri.Core.Enums;
using Kalenteri.Core.Models;

namespace Kalenteri.Application.Interfaces;

public interface IReservationClassifier
{
    ReservationCategory? Classify(PoolReservation reservation);
}