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
	/// FillDecalBase, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// Default of TerrainDecalBase.TangentSpaceEnable: true in FC26.<br/>
	/// Default of TerrainDecalBase.StickToTerrain: true in FC26.<br/>
	/// </remarks>
	public interface IFillDecalBase :
		ITerrainDecalBase
	{
		/// <remarks>
		/// ControlPoints: 'Vec3[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		new IList<IVec3> ControlPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TessellationGridMaxSubDivision: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 50 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		new int TessellationGridMaxSubDivision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TessellationGridSize: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		new float TessellationGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
