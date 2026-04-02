using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//Carga la taxonomia de cada especimen
public class Imagen : MonoBehaviour 
{	
	public Button[] HabilitarImagenes;
	// Use this for initialization
    void Start()
    {    	
    	Scene scene=SceneManager.GetActiveScene();	 
		switch (scene.name)
		{
			case "ENiebla":
		 		Aparecer_DesaparecerImagen(0);
		 		break;

		 	case "EAqua":
				Aparecer_DesaparecerImagen(14);
		 		break;

		 	case "ETerra":
		 		Aparecer_DesaparecerImagen(28);
		 		break;	
		 		
		 	case "EExoticas":
		 		Aparecer_DesaparecerImagen(42);
		 		break;		 		 	
		} 
    }
	

 	private void Aparecer_DesaparecerImagen(int b) 
 	{
 		for (int recorredor = 0; recorredor < HabilitarImagenes.Length; recorredor++)
 		{
 		 	int comprueba = recorredor ; 
       	    HabilitarImagenes[comprueba].onClick.AddListener( () => ActivarEspecimenes( comprueba,b ) );
 		} 		
 	} 

 	//////////////////////////////////////////////////////
	////////////
	//////////////////////////////////////////////////////

 	private void ActivarEspecimenes(int comprobador,int Imagen) 
 	{
		var tex = new Texture2D(64,64);
		string conn = "URI=file:" + Application.dataPath + "/Plugins/Informacion.db"; //Direccion en donde se ubica la base de datos
		IDbConnection dbconn;
		dbconn = (IDbConnection) new SqliteConnection(conn);
		dbconn.Open(); //Open connection to the database.
	     
		IDbCommand dbcmd = dbconn.CreateCommand();       
		string sqlQuery = "SELECT Imagen FROM Imagenes WHERE Id="+(comprobador+Imagen+1);//El info es el nombre de la base de datos que se esta usando
		dbcmd.CommandText = sqlQuery;
		     
		IDataReader reader = dbcmd.ExecuteReader();
		while (reader.Read())
		{         
		    byte[] img = (byte[])reader["Imagen"];
		    tex.LoadImage(img);
		    GetComponent<Image>().sprite = Sprite.Create(tex, new Rect(0, 0, tex.width,tex.height ), new Vector2(0.5f, 0.5f));
		}

		reader.Close();
		reader=null;
		dbcmd.Dispose();
		dbcmd = null;
		dbconn.Close();
		dbconn = null;
 	}
}
