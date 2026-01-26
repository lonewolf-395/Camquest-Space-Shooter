
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Listener : MonoBehaviour
{
    private Thread thread;
    private UdpClient udpServer;
    private bool isRunning = true;

    public int connectionPort = 25001;

    // Output data
    // public Vector2 Whatever you want;

    void Start()
    {
        thread = new Thread(GetData);
        thread.IsBackground = true;
        thread.Start();
    }

    void GetData()
    {
        try
        {
            udpServer = new UdpClient(connectionPort);
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, connectionPort);

            while (isRunning)
            {
                if (udpServer.Available > 0)
                {
                    byte[] receivedBytes = udpServer.Receive(ref remoteEndPoint);
                    string dataReceived = Encoding.UTF8.GetString(receivedBytes);
                    ParseData(dataReceived);
                }

                Thread.Sleep(5);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("UDP Error: " + e.Message);
        }
        finally
        {
            Cleanup();
        }
    }

    string Direction="Standing";
    string Flick ="None";
    void ParseData(string data)
    {
        // Expected format:
        // whatever you defined in your python file

        string[] values = data.Split(' ');
        if (values.Length < 4) return;

        try
        {
             Direction = values[1];
             Flick = values[3]; 
            
            //Coordinate.x = float.Parse(values[1]);
            //Coordinate.y = float.Parse(values[2]);
            //indices depend on the format of the data sent

        }
        catch
        {
            // Ignore malformed packets
        }
    }

    void OnApplicationQuit()
    {
        isRunning = false;
        thread.Join();
        Cleanup();
    }

    public void Cleanup()
    {
        if (udpServer != null)
        {
            udpServer.Close();
            udpServer = null;
        }
    }
    public Vector3 edit= new Vector3 (0.05f,0f,0f);
    public GameObject Bullet_1;
    public GameObject Bullet_2;
    public GameObject Bullet_3;
    public Transform firepoint;
    public float FireCooldown=0.5f;
    private float LastFiredTime=0f;

    void Update()
    {
        if (Direction == "Right")
        {
            transform.position+=edit;
        
        }
        else if (Direction == "Left")
        {
            transform.position-=edit;
           
        }

        if (Flick == "Index")
        {
            if(Time.time>LastFiredTime+FireCooldown)
            {
                Instantiate(Bullet_1,firepoint.position,firepoint.rotation);
                LastFiredTime=Time.time;
            }
        }
        else if (Flick == "Middle")
        {
            if(Time.time>LastFiredTime+FireCooldown){
                Instantiate(Bullet_2,firepoint.position,firepoint.rotation);
                LastFiredTime=Time.time;
            }
        }
        else if (Flick == "Ring")
        {
            if(Time.time>LastFiredTime+FireCooldown){
                Instantiate(Bullet_3,firepoint.position,firepoint.rotation);
                LastFiredTime=Time.time;
            }
        }
    }
}