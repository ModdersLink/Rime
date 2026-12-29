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
	/// LightmapGenEntityData, declared in FC25, FC26, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25.<br/>
	/// </remarks>
	public interface ILightmapGenEntityData :
		IEntityData
	{
		/// <remarks>
		/// Meshes: 'LightmapGenMeshInstance[]' in FC25, FC26, Madden25.<br/>
		/// Flags: none in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IList<ILightmapGenMeshInstance> Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubWorldName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string SubWorldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
