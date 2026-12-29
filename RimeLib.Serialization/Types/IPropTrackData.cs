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
	/// PropTrackData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPropTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// Prop: 'PropDefinition' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPropDefinition? Prop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'PropKeyframe[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPropKeyframe> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentPropertiesOverride: 'AttachableComponentAttachmentOverride' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAttachableComponentAttachmentOverride? AttachmentPropertiesOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
