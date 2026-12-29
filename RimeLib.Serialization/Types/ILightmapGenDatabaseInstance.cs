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
	/// LightmapGenDatabaseInstance, declared in FC25, FC26, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25.<br/>
	/// </remarks>
	public interface ILightmapGenDatabaseInstance
	{
		/// <remarks>
		/// Parts: 'LightmapGenDatabasePart[]' in FC25, FC26, Madden25.<br/>
		/// Flags: none in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IList<ILightmapGenDatabasePart> Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DbGuid: 'Guid' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		Guid DbGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
