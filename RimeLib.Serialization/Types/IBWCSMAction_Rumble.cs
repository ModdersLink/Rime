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
	/// BWCSMAction_Rumble, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Beyond, Contact, Morrison.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_Rumble :
		IBWCSMAction,
		IBWCSMPresentationAction
	{
		/// <remarks>
		/// IntensityCurve: 'FloatCurve' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFloatCurve? IntensityCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Low: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float Low
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// High: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float High
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopRumbleOnDeactivate: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool StopRumbleOnDeactivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlledCharacterInstigator: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool ControlledCharacterInstigator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlledCharacter: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool ControlledCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Always: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool Always
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
