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
	/// AIFormationEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAIFormationEntityData :
		IEntityData
	{
		/// <remarks>
		/// Formation: 'FormationAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IFormationAsset? Formation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSet: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool AutoSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
