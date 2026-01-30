using System;
using System.Collections.Generic;
using System.Text;

namespace DisponseTask
{
    class Owner : IDisposable
    {
        private bool disposed = false;
        private Child child = new Child();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed) return;

            if (disposing)
            {
                child?.Dispose();
            }

            disposed = true;
        }
    }
}
