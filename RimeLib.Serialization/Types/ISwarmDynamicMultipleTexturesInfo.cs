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
	/// SwarmDynamicMultipleTexturesInfo, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISwarmDynamicMultipleTexturesInfo :
		ISwarmTextureArrayInfo
	{
		/// <remarks>
		/// DynamicTextureNames: 'CString[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<string> DynamicTextureNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxWidth: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		int MaxWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeight: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		int MaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
