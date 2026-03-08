namespace API.JulenTestak
{
    public class EskaerakControllerTestak
    {
        // get metodoaren testak

        public void Get_Eskaerak_Badaude_Ok_Itzuliko_Du()
        {

        }

        public void Get_Eskaerarik_Ez_Badago_Zerrenda_Hutsa_Itzuliko_Du()
        {

        }
        public void Get_Exception_Gertatzen_Bada_Exception_Botako_Du()
        {

        }

        // get parametroekin metodoaren testak

        public void Get_Eskaera_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }

        public void Get_Eskaera_Existitzen_Denean_Datuak_Ondo_Itzuliko_Ditu()
        {

        }
        public void Get_Eskaera_Osagairik_Ez_Badauka_Osagai_Zerrenda_Hutsa_Itzuliko_Du()
        {

        }
        public void Get_Parametroekin_Exception_Gertatzen_Bada_Exception_Botako_Du()
        {

        }

        // getpendienteak metodoaren testak

        public void GetPendienteak_EskaeraPendienteak_Badaude_Ok_Itzuliko_Du()
        {

        }

        public void GetPendienteak_EskaeraPendienteak_Ez_Badago_Zerrenda_Hutsa_Itzuliko_Du()
        {

        }
        public void GetPendienteak_Parametroekin_Exception_Gertatzen_Bada_Exception_Botako_Du()
        {

        }

        // getbukatuak metodoaren testak

        public void GetBukatuak_EskaeraBukatuak_Badaude_Ok_Itzuliko_Du()
        {

        }
        public void GetBukatuak_EskaeraBukatuak_Ez_Badago_Zerrenda_Hutsa_Itzuliko_Du()
        {

        }
        public void GetBukatuak_Parametroekin_Exception_Gertatzen_Bada_Exception_Botako_Du()
        {

        }

        // post metodoaren testak

        public void Post_Lehen_Eskaera_Denean_EskaeraZenbakia_1_Eta_CreatedAt_Itzuliko_Du()
        {

        }

        public void Post_Aurreko_Eskaerak_Badaude_EskaeraZenbakia_Inkrementatuko_Du_Eta_CreatedAt_Itzuliko_Du()
        {

        }
        public void Post_Save_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }
        public void Post_Parametroekin_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }

        // put metodoaren testak

        public void Put_Eskaera_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void Put_Eskaera_Existitzen_Denean_NoContent_Itzuliko_Du()
        {

        }
        public void Put_Update_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }
        public void Put_Parametroekin_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }

        // delete metodoaren testak

        public void Delete_Eskaera_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void Delete_Eskaera_Existitzen_Denean_NoContent_Itzuliko_Du()
        {

        }
        public void Delete_Delete_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }
        public void Delete_Parametroekin_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }

        // markascompleted metodoaren testak

        public void MarkAsCompleted_Eskaera_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void MarkAsCompleted_Eskaera_Osagaiekin_Dagoenean_Stock_Eguneratuko_Du_Eta_NoContent_Itzuliko_Du()
        {

        }
        public void MarkAsCompleted_Eskaera_Osagairik_Ez_Duenean_NoContent_Itzuliko_Du()
        {

        }
        public void MarkAsCompleted_Update_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }
        public void MarkAsCompleted_Parametroekin_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }


        // geteskaeraosagaiak metodoaren testak

        public void GetEskaeraOsagaiak_Osagaiak_Badaude_Ok_Itzuliko_Du()
        {

        }
        public void GetEskaeraOsagaiak_Osagairik_Ez_Badago_Zerrenda_Hutsa_Itzuliko_Du()
        {

        }
        public void GetEskaeraOsagaiak_Parametroekin_Exception_Gertatzen_Bada_Exception_Botako_Du()
        {

        }

        // addosagaiatoeskaera metodoaren testak

        public void AddOsagaiaToEskaera_Dto_Nulua_Badago_BadRequest_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Dto_Datuak_Baliogabeak_Direnean_BadRequest_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Eskaera_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Osagaia_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Erlazioa_Existitzen_Denean_Kopurua_Eguneratuko_Du_Eta_Created_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Erlazioa_Ez_Denean_Erlazio_Berria_Sortuko_Du_Eta_Created_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_EskaerarenTotala_Ondo_Kalkulatzen_Da_Created_Itzuliko_Du()
        {

        }
        public void AddOsagaiaToEskaera_Save_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }

        // removeosagaiafromeskaera metodoaren testak

        public void RemoveOsagaiaFromEskaera_Erlazioa_Ez_Badago_NotFound_Itzuliko_Du()
        {

        }
        public void RemoveOsagaiaFromEskaera_Erlazioa_Existitzen_Denean_NoContent_Itzuliko_Du()
        {

        }
        public void RemoveOsagaiaFromEskaera_Totala_Ondo_Kalkulatzen_Da_NoContent_Itzuliko_Du()
        {

        }
        public void RemoveOsagaiaFromEskaera_Delete_Edo_Commit_Egiterakoan_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }
        public void RemoveOsagaiaFromEskaera_Parametroekin_Exception_Gertatzen_Bada_500_Itzuliko_Du()
        {

        }


        // eskaeradto klasearen testak


        // EskaeraDetailDto klasearen testak


        // EskaeraCreateDto klasearen testak


        // EskaeraUpdateDto klasearen testak


        // EskaeraOsagaiaDto klasearen testak


        // EskaeraOsagaiaCreateDto klasearen testak


    }
}
