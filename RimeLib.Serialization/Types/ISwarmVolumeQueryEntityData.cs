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
	/// SwarmVolumeQueryEntityData, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISwarmVolumeQueryEntityData :
		IEntityData,
		ISwarmBaseQueryEntityData
	{
		/// <remarks>
		/// Points: 'Vec3[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IVec3> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PercentageOfAgentsAffected: 'Int32' in Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison.<br/>
		/// Default: 100 in Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		new int PercentageOfAgentsAffected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 100.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResults: 'UInt32' in Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison.<br/>
		/// Default: 512 in Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		new uint MaxResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
