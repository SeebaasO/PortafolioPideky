namespace PortafolioPideky.Templates
{
    public class TemplateEmail
    {
        public string Template { get; set; }

        public TemplateEmail (string message)
        {
            Template = "<html xmlns=\"https://www.w3.org/1999/xhtml\">" +
                                "<head>" +
                                    "<title>Procesamiento SP Fallido</title>" +
                                    "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\" />" +
                                    "<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />" +
                                    "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0 \" />" +
                                "</head>" +

                                "<body class=\"em_body\" style=\"margin:0px; padding:0px;\" bgcolor=\"#ffffff\">" +
                                    "<table class=\"em_full_wrap\" valign=\"top\" style=\"width:700px;\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"" +
                                        "bgcolor=\"#ffffff\" align=\"center\">" +
                                        "<tbody>" +
                                        "    <tr>" +
                                        "        <td valign=\"top\" align=\"center\">" +
                                        "            <table class=\"em_main_table\" style=\"width:700px;\" width=\"700\" cellspacing=\"0\" cellpadding=\"0\"" +
                                        "                border=\"0\" align=\"center\">" +
                                        "                <tbody>" +
                                        "                    <tr>" +
                                        "                        <td valign=\"top\" align=\"center\" bgcolor=\"#ffffff\"" +
                                        "                            style=\"margin-top: 50px;margin-bottom: 10px; display:block; font-family:Arial, sans-serif; font-size:30px; line-height:34px; max-width:700px;\">" +
                                        "                            <table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\">" +
                                        "                                <tbody>" +
                                        "                                    <tr>" +
                                        "                                        <td valign=\"top\" align=\"center\"><img class=\"em_img\" alt=\"Logo\"" +
                                        "                                                style=\"display:block; font-family:Arial, sans-serif; font-size:30px; margin-top: 30px; line-height:34px; max-width:700px;\"" +
                                        "                                                src=\"https://etix-nutresa-sync-upload.celuwebcloud.com/images/recursos-app/celuweb/cw.png\"" +
                                        "                                                width=\"45px\" border=\"0\" height=\"45px\"><br>" +
                                        "                                        </td>" +
                                        "                                    <tr>" +
                                        "                                </tbody>" +
                                        "                            </table>" +
                                        "                        </td>" +
                                        "                    </tr>" +
                                        "                </tbody>" +
                                        "            </table>" +
                                        "        </td>" +
                                        "    </tr>" +
                                        "    <tr>" +
                                        "        <td style=\"padding:35px 70px 30px;\" class=\"em_padd\" valign=\"top\" bgcolor=\"#f6f7f8\" align=\"center\">" +
                                        "            <table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\">" +
                                        "                <tbody>" +
                                        "                    <tr>" +
                                        "                        <td style=\"font-family:'Open Sans', Arial, sans-serif; font-size:16px; line-height:30px; color:#3b5998;\"" +
                                        "                            valign=\"top\" align=\"center\">" +
                                        $"                            {message}" +                                        
                                        "                        </td>" +
                                        "                    </tr>" +
                                        "                    <tr>" +
                                        "                        <td style=\"font-size:0px; line-height:0px; height:15px;\" height=\"15\">" +
                                        "                            &nbsp;</td>" +
                                        "                    </tr>" +
                                        "                    <tr>" +
                                        "                        <td class=\"em_h20\" style=\"font-size:0px; line-height:0px; height:25px;\" height=\"25\">" +
                                        "                            &nbsp;</td>" +
                                        "                    </tr>" +
                                        "                    <tr>" +
                                        "                        <td style=\"font-family:'Open Sans', Arial, sans-serif; font-size:18px; line-height:22px; color:#3b5998; letter-spacing:2px; padding-bottom:12px;\"" +
                                        "                            valign=\"top\" align=\"center\">Por favor no responda este correo." +
                                        "                        </td>" +
                                        "                    </tr>" +
                                        "                </tbody>" +
                                        "            </table>" +
                                        "        </td>" +
                                        "    </tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</body>" +
                                "</html>";
        }
    }
}
