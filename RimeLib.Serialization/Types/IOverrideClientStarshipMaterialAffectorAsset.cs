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
	/// OverrideClientStarshipMaterialAffectorAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IOverrideClientStarshipMaterialAffectorAsset :
		IDirectionalAffectorAsset
	{
		/// <remarks>
		/// MaterialOverride: 'MaterialDecl' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { Packed: 0 } in Incom.<br/>
		/// </remarks>
		IMaterialDecl MaterialOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
