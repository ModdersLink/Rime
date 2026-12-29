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
	/// UIPlayerRemovedFromGameReason, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IUIPlayerRemovedFromGameReason
	{
		/// <remarks>
		/// TextSid: 'LocalizedStringId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? TextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reason: 'PlayerRemovedFromGameReason' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1554142309 in Kingston.<br/>
		/// </remarks>
		PlayerRemovedFromGameReason Reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
