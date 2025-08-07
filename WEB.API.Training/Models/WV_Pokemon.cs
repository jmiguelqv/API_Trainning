using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Hyland.Unity;

namespace WEB.API.Training.Models
{
    public static class WV_Pokemon
    {

        public static dynamic CrearPokemon(Hyland.Unity.Application app,  List<string> pokemones) { 

            //Access the WorkView module.
            Hyland.Unity.WorkView.WorkView wvModule = app.WorkView;

            //Get a WorkView application to work with.
            Hyland.Unity.WorkView.Application wvApplication = wvModule.Applications.Find("Gestion de Pokemon");

            //Access the WorkView class "Customer".
            Hyland.Unity.WorkView.Class customerClass = wvApplication.Classes.Find("Pokemon");


            //Set variables for attribute values.
            foreach (string pokemonName in pokemones)
            {
                //Create a WorkView "Customer" Object and set attributes.
                Hyland.Unity.WorkView.Object customerObject = customerClass.CreateObject();
                Hyland.Unity.WorkView.AttributeValueModifier valueModifier = customerObject.CreateAttributeValueModifier();
        
    
                valueModifier.SetAttributeValue("Nombre", pokemonName);
                valueModifier.ApplyChanges();
            }

            return pokemones;
        }
    }
}