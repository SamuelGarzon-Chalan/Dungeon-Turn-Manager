using System;
using System.Collections.Generic;
using System.Text;

namespace Dungeon_Turn_Manager
{
    public class Heroes
    {
        public string Names { get; set; }
        public string Classofheroes { get; set; }
        public int Damage { get; set; }


        public Heroes(string name, string classofherpes, int damage)
        {
            Names = name;
            Classofheroes = classofherpes;
            Damage = damage;
        }
    }
}

