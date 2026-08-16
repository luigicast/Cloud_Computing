/*
Luis Castañeda. Cloud Computing 7C.
August 2026.
*/

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace DiningPhilosophers
{
    public class Fork
    {
        // Handle monitor operations simpler without the use of {} structure
        private readonly object _lockObject = new object();

        // Acquire fork
        public void Acquire()
        {
            System.Threading.Monitor.Enter(_lockObject);
        }

        // Release fork
        public void Release()
        {
            System.Threading.Monitor.Exit(_lockObject);
        }
    }

    public class Philosopher
    {
        public int Id { get; set; }

        public Philosopher(int id)
        {
            Id = id;
        }

        // Based on presentation's skeleton, with OOP paradigm
        public void Dining(Fork left, Fork right)
        {
            int mealsConsumed = 0;
            
            // To be personalized
            int mealsLimit = 10;

            while (mealsConsumed < mealsLimit)
            {
                Console.WriteLine("Philosopher " + Id + " thinking ...\n");

                int randomTime1 = Random.Shared.Next(100, 500);
                Thread.Sleep(randomTime1);

                if (Id % 2 == 0)
                {
                    left.Acquire();
                    right.Acquire();
                }
                else
                {
                    right.Acquire();
                    left.Acquire();
                }

                Console.WriteLine("Philosopher " + Id + " eating (" + (mealsConsumed + 1) + " time) ...\n");
                int randomTime2 = Random.Shared.Next(100, 500);
                Thread.Sleep(randomTime2);
                left.Release();
                right.Release();

                mealsConsumed++;
            }
        }
    }

    public class Program
    {
        static async Task Main(string[] args)
        {
            // 5 forks, 5 philosophers
            int n = 5;

            // Initialize and populate lists of forks and philosophers
            List<Fork> forks = new List<Fork>();
            List<Philosopher> philosophers = new List<Philosopher>();

            for (int i = 0; i < n; i++)
            {
                forks.Add(new Fork());
                philosophers.Add(new Philosopher(i+1));
            }

            // Create list of dining combinations
            var diner = new List<(Philosopher, Fork, Fork)>();

            for (int i = 0; i < n; i++)
            {
                diner.Add((philosophers[i], forks[i], forks[(i + 1) % n]));
            }

            // Initialize list of threads
            List<Task> threads = new List<Task>();

            // Iterate correctly over each philosopher
            foreach (var (philosopher, left, right) in diner)
            {
                Task thr = Task.Run(() => philosopher.Dining(left, right));
                threads.Add(thr);
            }

            // Wait for all threads to be executed
            await Task.WhenAll(threads);
        }
    }
}
