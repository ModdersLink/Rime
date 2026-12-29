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
	/// AggregateVolumeProperty, declared in FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IAggregateVolumeProperty :
		IVolumeProperty
	{
		/// <remarks>
		/// Children: 'VolumeProperty[]' in FC25, Madden25, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IVolumeProperty?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
