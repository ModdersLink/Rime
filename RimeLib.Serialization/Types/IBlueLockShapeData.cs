///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BlueLockShapeData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IBlueLockShapeData :
		IAsset
	{
		/// <remarks>
		/// Triangles: 'BluTriangleData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBluTriangleData> Triangles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'BluShapeKeyData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBluShapeKeyData?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutsideEdges: 'BluEdgeData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBluEdgeData> OutsideEdges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryFormation: 'BlueLockFormationData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IBlueLockFormationData? PrimaryFormation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateFormations: 'BlueLockFormationData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBlueLockFormationData?> AlternateFormations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BacklineFillSettings: 'BlueLockBacklineFillSettings' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { FilledBacklineWidth: 0.85, MaxVerticalFillAmount: 0.2, MaxShiftDistance: 10.0, MinShiftDistance: 3.0, MaxLatteralFillAmount: 0.75, EnableBacklineFill: true } in FC26.<br/>
		/// </remarks>
		IBlueLockBacklineFillSettings BacklineFillSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeType: 'BlueLockShapeType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		BlueLockShapeType ShapeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsideClampingSmoothness: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float OffsideClampingSmoothness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
