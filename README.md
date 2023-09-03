# Base64toPDF

The purpose of this libary is to take a base64 string from t_order_consignment_label and save it to a pdf . It is a standalone .Net console application, compatabile with .NET Framework v4.6.2.

To run, build the project in VisualStudio and copy the contents of the Debug to required destination.

It is best to test through command line.

The following command line arguments are taken:
1) printer_name. string. Required.
2) file_path. string. Required.
3) paper_size. string. Optional. Defaults to "152x100mm"
4) delete. Boolean. Optional. Defauls to false(0).
5) num_copies. int. Optional. Defaults to 1.

It is part of a family of libraries to handle api labels for iWMS Australasia's WA implemntations:
* URLtoBase64. Save a label to a base64 encoded string (t_order_consignment label).
* Base64toPDF. Decode a base64 encoded label and write it to file (.pdf)
* PrintPDF. Print PDF.
