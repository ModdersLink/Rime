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
	/// ListenTrigger_SlideProtection, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 120 in Madden25, 116 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_SlideProtection :
		IListenTrigger
	{
		/// <remarks>
		/// ProtectionType: 'ProtectionTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		ProtectionTypeEnum ProtectionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
