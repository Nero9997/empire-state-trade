using Godot;
using System;

public partial class ViewController : Node
{
	public static ViewController Instance {get; private set;}

	//planet being viewed
	public Planet currentPlanet;

	//planet being viewed properties
	public int planetWorkForce;
	public int planetPopulation;
	public string[] planetSpecialization;
	public string planetType;
	public string planetSize;
	public int buildingPlots;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}
	public void assignAllVariables()
	{
		planetWorkForce = currentPlanet.returnWorkForce();
		planetPopulation = currentPlanet.returnPopulation();
		planetSpecialization = currentPlanet.returnSpeicalizations();
		planetType = currentPlanet.returnPlanetType();
		planetSize = currentPlanet.returnPlanetSize();
		buildingPlots = currentPlanet.returnBuildingPlots();
	}
	public int assignWorkForce()
	{
		return planetWorkForce;
	}
	
	public int assignPopulation()
	{
		return planetPopulation;
	}
	
	public string[] assignPlanetSpecialization()
	{
		return planetSpecialization;
	}
	public string assignPlanetType()
	{
		return planetType;
	}
	public string assignPlanetSize()
	{
		return planetSize;
	}
	public int assignBuildingPlot()
	{
		return buildingPlots;
	}

}
