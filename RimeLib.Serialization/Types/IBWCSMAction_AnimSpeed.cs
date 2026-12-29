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
	/// BWCSMAction_AnimSpeed, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_AnimSpeed :
		IBWCSMAction
	{
		/// <remarks>
		/// Modifier: 'FloatProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IFloatProvider? Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'AnimSpeed_ModifierMode' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		AnimSpeed_ModifierMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaseIn: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float EaseIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaseOut: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float EaseOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
