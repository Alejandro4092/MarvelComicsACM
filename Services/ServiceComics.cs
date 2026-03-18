using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using MarvelComicsACM.Models;
using Newtonsoft.Json;

namespace MarvelComicsACM.Services
{
    public class ServiceComics
    {
        public async Task<ComicList> GetComicAsync(string query)
        {
            WebClient client = new WebClient();
            client.Headers["content-type"] = "application/json";
            string url = "https://marvel.emreparker.com/v1/search/issues?q=" + query + "&limit=10";
            string data = await client.DownloadStringTaskAsync(url);
            ComicList comics = JsonConvert.DeserializeObject<ComicList>(data);
            return comics;
        }
    }
}
