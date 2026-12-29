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
	/// BWCSMAction_SetAudioComponentParameter, declared in Beyond, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetAudioComponentParameter :
		IBWCSMAction
	{
		/// <remarks>
		/// Parameter: 'CString' in Beyond, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: "" in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		string Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: 0.0 in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliedForLifetime: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool AppliedForLifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Relative: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Relative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
