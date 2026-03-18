using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace MarvelComicsACM.Models
{
    public class ComicList
    {
        [JsonProperty("items")]
        public List<Comic> Comics { get; set; }
    }
}
