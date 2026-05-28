using System;
using lab_ecuatiagr2;

namespace lab_ecuatiagr2
{
    internal class Program
    {
        static double a, b, c;
        static double delta;
        static string sol1, sol2;

        static IntPtr eventABCReady;
        static IntPtr eventDeltaReady;
        static IntPtr eventX1Ready;
        static IntPtr eventX2Ready;
        static IntPtr eventAfisareGata;

        static WinApiClass.LPTHREAD_START_ROUTINE pointer_thCoef;
        static WinApiClass.LPTHREAD_START_ROUTINE pointer_thDelta;
        static WinApiClass.LPTHREAD_START_ROUTINE pointer_thX1;
        static WinApiClass.LPTHREAD_START_ROUTINE pointer_thX2;
        static WinApiClass.LPTHREAD_START_ROUTINE pointer_thAfisare;

        static void Main(string[] args)
        {
            eventABCReady = WinApiClass.CreateEvent(IntPtr.Zero, true, false, null);
            eventDeltaReady = WinApiClass.CreateEvent(IntPtr.Zero, true, false, null);
            eventX1Ready = WinApiClass.CreateEvent(IntPtr.Zero, true, false, null);
            eventX2Ready = WinApiClass.CreateEvent(IntPtr.Zero, true, false, null);
            eventAfisareGata = WinApiClass.CreateEvent(IntPtr.Zero, true, false, null);

            WinApiClass.ResetEvent(eventABCReady);
            WinApiClass.ResetEvent(eventDeltaReady);
            WinApiClass.ResetEvent(eventX1Ready);
            WinApiClass.ResetEvent(eventX2Ready);
            WinApiClass.ResetEvent(eventAfisareGata);

            //asignare pointeri la functiile declarate mai jos
            pointer_thCoef = ThreadCoeficienti;
            pointer_thDelta = ThreadDelta;
            pointer_thX1 = ThreadX1;
            pointer_thX2 = ThreadX2;
            pointer_thAfisare = ThreadAfisare;

            uint id;

            WinApiClass.CreateThread(IntPtr.Zero, 0, pointer_thCoef, IntPtr.Zero, 0, out id);
            WinApiClass.CreateThread(IntPtr.Zero, 0, pointer_thDelta, IntPtr.Zero, 0, out id);
            WinApiClass.CreateThread(IntPtr.Zero, 0, pointer_thX1, IntPtr.Zero, 0, out id);
            WinApiClass.CreateThread(IntPtr.Zero, 0, pointer_thX2, IntPtr.Zero, 0, out id);
            WinApiClass.CreateThread(IntPtr.Zero, 0, pointer_thAfisare, IntPtr.Zero, 0, out id);

            WinApiClass.WaitForSingleObject(eventAfisareGata, WinApiClass.INFINITE);
           
            Console.ReadLine();
        }

        static uint ThreadCoeficienti(IntPtr param)
        {
            Console.Write("a = ");
            a = double.Parse(Console.ReadLine());

            while (a == 0)
            {
                Console.WriteLine("a nu poate fi 0!");
                Console.Write("a = ");
                a = double.Parse(Console.ReadLine());
            }

            Console.Write("b = ");
            b = double.Parse(Console.ReadLine());

            Console.Write("c = ");
            c = double.Parse(Console.ReadLine());

            WinApiClass.SetEvent(eventABCReady);//anunt ca coeficientii au fost cititi
            return 0;
        }

        static uint ThreadDelta(IntPtr param)
        {
            WinApiClass.WaitForSingleObject(eventABCReady, WinApiClass.INFINITE);//astept pana cand coeficientii au fost cititi

            delta = b * b - 4 * a * c;

            WinApiClass.SetEvent(eventDeltaReady);//anunt ca delta a fost calculata
            return 0;
        }

        static uint ThreadX1(IntPtr param)
        {
            WinApiClass.WaitForSingleObject(eventDeltaReady, WinApiClass.INFINITE);

            if (delta > 0)
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                sol1 = x1.ToString();
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                sol1 = x.ToString();
            }
            else
            {
                double real = -b / (2 * a);
                double imaginar = Math.Sqrt(-delta) / (2 * a);
                sol1 = real + " + " + imaginar + "i";
            }

            WinApiClass.SetEvent(eventX1Ready);
            return 0;
        }

        static uint ThreadX2(IntPtr param)
        {
            WinApiClass.WaitForSingleObject(eventDeltaReady, WinApiClass.INFINITE);

            if (delta > 0)
            {
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                sol2 = x2.ToString();
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                sol2 = x.ToString();
            }
            else
            {
                double real = -b / (2 * a);
                double imaginar = Math.Sqrt(-delta) / (2 * a);
                sol2 = real + " - " + imaginar + "i";
            }

            WinApiClass.SetEvent(eventX2Ready);
            return 0;
        }

        static uint ThreadAfisare(IntPtr param)
        {
            IntPtr[] events = { eventX1Ready, eventX2Ready };

            WinApiClass.WaitForMultipleObjects((uint)events.Length, events, true, WinApiClass.INFINITE);

            Console.WriteLine("\nRezultate:");
            Console.WriteLine("Delta = " + delta);
            Console.WriteLine("x1 = " + sol1);
            Console.WriteLine("x2 = " + sol2);

            WinApiClass.SetEvent(eventAfisareGata);
            return 0;
        }
    }
}