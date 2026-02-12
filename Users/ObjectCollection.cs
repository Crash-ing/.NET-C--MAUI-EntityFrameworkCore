using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User
{
    public class ObjectCollection           // klase, kas satur objektu kolekciju
    {
        public ObjectCollection() {
            objList = new List<Object>();   // konstruktors, kas inicializē sarakstu
        }

        List<Object> objList;       // saraksts, kas satur objektus

        public List<Object> ObjList { get => objList; set => objList = value; } // īpašība, kas ļauj piekļūt un iestatīt sarakstu

    }
}
