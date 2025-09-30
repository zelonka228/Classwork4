using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    public class TimeInterval
    {
        protected int startHours;
        protected int startMinutes;

        protected int endHours;
        protected int endMinutes;

        public TimeInterval(int startHours, int startMinutes, int endHours, int endMinutes)
        {
            if (startHours >= 0 && startHours <= 24)
                this.startHours = startHours;
            else
                throw new ArgumentException("Невірний аргумент startHours.");

            if (startMinutes >= 0 && startMinutes < 60)
                this.startMinutes = startMinutes;
            else
                throw new ArgumentException("Невірний аргумент startMinutes.");

            if (endHours >= 0 && endHours <= 24)
                this.endHours = endHours;
            else
                throw new ArgumentException("Невірний аргумент endHours.");

            if (endMinutes >= 0 && endMinutes < 60)
                this.endMinutes = endMinutes;
            else
                throw new ArgumentException("Невірний аргумент endMinutes.");

            if (startHours > endHours || (startHours == endHours && startMinutes > endMinutes))
                throw new ArgumentException("Початкова межа не може бути більше за кінцеву.");
        }

        public TimeInterval(string period)
        {
            if (string.IsNullOrWhiteSpace(period))
                throw new ArgumentException("Невірний формат рядка.");

            string[] parts = period.Split('-');
            if (parts.Length != 2)
                throw new ArgumentException("Невірний формат рядка.");

            string[] partsBegin = parts[0].Split(":");
            string[] partsEnd = parts[1].Split(":");

            if (partsBegin.Length != 2 || partsEnd.Length != 2)
                throw new ArgumentException("Невірний формат рядка.");

            int hoursBegin = int.Parse(partsBegin[0]);
            int minutesBegin = int.Parse(partsBegin[1]);

            int hoursEnd = int.Parse(partsEnd[0]);
            int minutesEnd = int.Parse(partsEnd[1]);

            if (hoursBegin < 0 || hoursBegin > 24 || hoursEnd < 0 || hoursEnd > 24)
                throw new ArgumentException("Невірна година.");
            if (minutesBegin < 0 || minutesBegin >= 60 || minutesEnd < 0 || minutesEnd >= 60)
                throw new ArgumentException("Невірні хвилини.");

            this.startHours = hoursBegin;
            this.startMinutes = minutesBegin;
            this.endHours = hoursEnd;
            this.endMinutes = minutesEnd;
        }

        public override string ToString()
        {
            return $"[{this.startHours:D2}:{this.startMinutes:D2}–{this.endHours:D2}:{this.endMinutes:D2}]";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is TimeInterval)) return false;
            var other = obj as TimeInterval;
            return this.startHours == other.startHours && this.startMinutes == other.startMinutes
                && this.endHours == other.endHours && this.endMinutes == other.endMinutes;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(startHours, startMinutes, endHours, endMinutes);
        }

        public static bool operator ==(TimeInterval a, TimeInterval b)
        {
            if (ReferenceEquals(a, b)) return true;
            if ((object)a == null || (object)b == null) return false;
            return a.Equals(b);
        }

        public static bool operator !=(TimeInterval a, TimeInterval b) => !(a == b);



        public int Length()
        {
            int start = startHours * 60 + startMinutes;
            int end = endHours * 60 + endMinutes;
            return end - start;
        }

        public bool Overlaps(TimeInterval other)
        {
            int start1 = startHours * 60 + startMinutes;
            int end1 = endHours * 60 + endMinutes;
            int start2 = other.startHours * 60 + other.startMinutes;
            int end2 = other.endHours * 60 + other.endMinutes;

            return start1 < end2 && start2 < end1;
        }

   
        public bool Overlaps(int minute)
        {
            int start = startHours * 60 + startMinutes;
            int end = endHours * 60 + endMinutes;
            return minute >= start && minute <= end;
        }

    
        public int this[int i]
        {
            get
            {
                return i switch
                {
                    0 => startHours * 60 + startMinutes,
                    1 => endHours * 60 + endMinutes,
                    _ => throw new IndexOutOfRangeException("Дозволені індекси: 0=start, 1=end")
                };
            }
        }

     
        public int this[string name]
        {
            get
            {
                if (string.Equals(name, "start", StringComparison.OrdinalIgnoreCase))
                    return startHours * 60 + startMinutes;
                if (string.Equals(name, "end", StringComparison.OrdinalIgnoreCase))
                    return endHours * 60 + endMinutes;
                throw new ArgumentException("Можливі значення: \"start\" або \"end\".");
            }
        }

       
        public static TimeInterval operator +(TimeInterval a, TimeInterval b)
        {
            int start = Math.Min(a.startHours * 60 + a.startMinutes, b.startHours * 60 + b.startMinutes);
            int end = Math.Max(a.endHours * 60 + a.endMinutes, b.endHours * 60 + b.endMinutes);
            return new TimeInterval(start / 60, start % 60, end / 60, end % 60);
        }

 
        public static TimeInterval operator *(TimeInterval a, TimeInterval b)
        {
            int start = Math.Max(a.startHours * 60 + a.startMinutes, b.startHours * 60 + b.startMinutes);
            int end = Math.Min(a.endHours * 60 + a.endMinutes, b.endHours * 60 + b.endMinutes);

            if (start >= end) return null; 

            return new TimeInterval(start / 60, start % 60, end / 60, end % 60);
        }

      

    }
}
