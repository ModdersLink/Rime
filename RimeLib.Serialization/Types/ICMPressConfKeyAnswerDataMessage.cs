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
	/// CMPressConfKeyAnswerDataMessage, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICMPressConfKeyAnswerDataMessage :
		IMessageCenter_MessageBase
	{
		/// <remarks>
		/// MurmurType: 'CMPressConfKeyAnswerMurmurType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CMPressConfKeyAnswerMurmurType MurmurType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
