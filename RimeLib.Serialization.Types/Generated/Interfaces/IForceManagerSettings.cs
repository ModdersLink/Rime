///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>ForceManagerSettings, in Warsaw.</summary>
public interface IForceManagerSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DrawBoundingVolumes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawExternalVectorField { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawPlanarVectorField { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSelectionBoundingVolumes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSelectionForceVectorField { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSelectionVectorField { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawStats { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawWindGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForcesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldArrow { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldCameraCentered { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldCellSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldCenterX { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldCenterY { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldCenterZ { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldEnableBaked { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldEnableCone { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldEnableSphere { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldEnableWind { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VectorFieldLockSelection { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldNormValue { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldPlanarHeightPosition { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldPointSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldSizeX { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldSizeY { get; set; }
	/// <summary>In Warsaw.</summary>
	float VectorFieldSizeZ { get; set; }
	/// <summary>In Warsaw.</summary>
	bool WindEnable { get; set; }
}
