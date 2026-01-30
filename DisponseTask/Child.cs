using System;
using System.Collections.Generic;
using System.Text;

namespace DisponseTask
{
    class Child : Parent
    {
        protected override void Dispose(bool disposing)
        {
            if (disposed) return;

            if (disposing)
            {
            }

            base.Dispose(disposing);
        }
    }
}
