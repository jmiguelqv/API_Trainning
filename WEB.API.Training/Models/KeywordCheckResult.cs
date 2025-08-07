using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB.API.Training.Models
{

        public class KeywordCheckResult
        {
            public long InputId { get; set; }           
            public bool Exists { get; set; }           
            public int MatchCount { get; set; }         
        }

}