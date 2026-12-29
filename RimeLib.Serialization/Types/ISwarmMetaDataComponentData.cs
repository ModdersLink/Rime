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
	/// SwarmMetaDataComponentData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of MetaDataComponentData.ObjectType: -2019186544 in FC26.<br/>
	/// </remarks>
	public interface ISwarmMetaDataComponentData :
		IMetaDataComponentData
	{
		/// <remarks>
		/// AllowPlacementAnimDataDeserialization: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, true in FC26.<br/>
		/// </remarks>
		bool AllowPlacementAnimDataDeserialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
