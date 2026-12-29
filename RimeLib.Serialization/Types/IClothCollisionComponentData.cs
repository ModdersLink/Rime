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
	/// ClothCollisionComponentData, declared in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IClothCollisionComponentData :
		IComponentData
	{
		/// <remarks>
		/// Geometries: 'ClothCollisionGeometry[]' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IClothCollisionGeometry?> Geometries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePartRange: 'UInt32[]' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<uint> SourcePartRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
