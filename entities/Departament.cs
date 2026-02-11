using System;
using System.Collections.Generic;
using System.Text;
using CourseGG.entities.enums;

namespace CourseGG.entities
{
    internal class Departament
    {

        public string Name { get; set; }

        public Departament() 
        {
          
        }

        public Departament (string name)
        {
            Name = name;
        }
    }
}
