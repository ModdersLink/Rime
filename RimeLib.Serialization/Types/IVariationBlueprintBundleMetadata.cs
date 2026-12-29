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
	/// VariationBlueprintBundleMetadata, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVariationBlueprintBundleMetadata :
		IBlueprintBundleMetadata
	{
		/// <remarks>
		/// VariationKey: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection VariationKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
