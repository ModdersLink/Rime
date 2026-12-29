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
	/// GameSplineData, declared in Casablanca, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of VectorShapeData.AllowRoll: true in Casablanca, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of VectorShapeData.AllowYawPitch: true in Incom, Walrus.<br/>
	/// </remarks>
	public interface IGameSplineData :
		ICustomSplineData
	{
		/// <remarks>
		/// Normals: 'Vec3[]' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new IList<IVec3> Normals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSamples: 'Int32' in Casablanca, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 5 in Casablanca, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		int NumSamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lengths: 'Float32[]' in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: none in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		IList<float> Lengths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineType: 'GameSplineType' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		GameSplineType SplineType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
