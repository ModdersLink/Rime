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
	/// ModsCloakComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IModsCloakComponentData :
		IModsComponentData
	{
		/// <remarks>
		/// VariationLink: 'VariationLink' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { VariationKey: 0, ObjectVariationHash: 0 } in PVZGW1.<br/>
		/// </remarks>
		IVariationLink VariationLink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectVariationEntry: 'MeshVariationEntry' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IMeshVariationEntry? ObjectVariationEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
