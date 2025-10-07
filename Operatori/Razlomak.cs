using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatori
{
    internal class Razlomak
    {
        int nazivnik, brojnik;
        public int Brojnik
        {
            get => brojnik;
            set => brojnik = value;
        }
        public int Nazivnik
        {
            get => nazivnik;
            set
            {
                if(value <= 0)
                    throw new Exception("Nazivnik nije pozitivan!");
                nazivnik = value;
                Skrati();
            }
        }
        public Razlomak(int brojnik, int nazivnik)
        {
            //this.brojnik vs. brojnik
            Brojnik = brojnik;
            Nazivnik = nazivnik;
        }
        void Skrati()
        {
            for(int i = 2; i <= nazivnik; i++)
            {
                while(nazivnik % i == 0 && brojnik % i == 0)
                {
                    nazivnik /= i;
                    brojnik /= i;
                }
            }
        }
        public static Razlomak operator +(Razlomak A, Razlomak B)
        {
            return new Razlomak(A.Brojnik * B.Nazivnik + B.Brojnik * A.Nazivnik,
                A.Nazivnik * B.Nazivnik);
        }
        public static Razlomak operator -(Razlomak A, Razlomak B)
        {
            return new Razlomak(A.Brojnik * B.Nazivnik - B.Brojnik * A.Nazivnik,
                A.Nazivnik * B.Nazivnik);
        }
        public static Razlomak operator *(Razlomak A, Razlomak B)
        {
            return new Razlomak(A.Brojnik * B.Brojnik,
                A.Nazivnik * B.Nazivnik);
        }
        public static Razlomak operator /(Razlomak A, Razlomak B)
        {
            if (B.Brojnik == 0)
                throw new DivideByZeroException("Dijeljenje nulom!");
            return (B.Brojnik < 0) ?
                new Razlomak(-A.Brojnik * B.Nazivnik,
                    -A.Nazivnik * B.Brojnik) :
                new Razlomak(A.Brojnik * B.Nazivnik,
                    A.Nazivnik * B.Brojnik);
        }
        public static explicit operator Razlomak(int n)
            => new Razlomak(n, 1);
        //public static implicit operator double(Razlomak A)
        //    => A.Brojnik / (1.0 * A.Nazivnik);
        public static bool operator true(Razlomak A)
            => A.Brojnik  == 1 && A.Nazivnik == 1;
        public static bool operator false(Razlomak A)
            => A.Brojnik == 0;
        public static Razlomak operator !(Razlomak A)
        {
            if (A.Brojnik == 0)
                return new(1, 1);
            else if (A.Brojnik == 1 && A.Nazivnik == 1)
                return new(0, 1);
            else
                return new(2, 1);
        }
        public override string ToString()
        {
            return Brojnik + "/" + Nazivnik;
        }
        public static bool operator ==(Razlomak A, Razlomak B)
        {
            if(A.Brojnik == B.Brojnik && A.Nazivnik == B.Nazivnik)
                return true;
            return false;
        }
        public static bool operator !=(Razlomak A, Razlomak B)
            => !(A == B);
        public override bool Equals(object? obj)
        {
            return obj is Razlomak && Equals(obj);
        }
        public bool Equals(Razlomak A)
        {
            return (Brojnik == A.Brojnik) && (Nazivnik == A.Nazivnik);
        }
        public override int GetHashCode()
            => HashCode.Combine(Brojnik, Nazivnik);
        public static Razlomak operator &(Razlomak A, Razlomak B)
        => A * B;
        public static Razlomak operator |(Razlomak A, Razlomak B)
        => A + B;
    }
}
