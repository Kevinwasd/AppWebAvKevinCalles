using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppPoliMusicV4.Models
{
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }

    }
}