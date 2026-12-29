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
	/// LightmapGenStaticState, declared in FC25, FC26, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25.<br/>
	/// </remarks>
	public interface ILightmapGenStaticState
	{
		/// <remarks>
		/// Meshes: 'LightmapGenMeshInstanceRef[]' in FC25, FC26, Madden25.<br/>
		/// Flags: none in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IList<ILightmapGenMeshInstanceRef> Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectLayers: 'Int32' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		int ObjectLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		byte FieldFlagChanged0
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
