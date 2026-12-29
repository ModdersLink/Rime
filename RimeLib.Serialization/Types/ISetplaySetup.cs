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
	/// SetplaySetup, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface ISetplaySetup
	{
		/// <remarks>
		/// SetplayRules: 'SetplayRule[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ISetplayRule> SetplayRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHalfStartSetplayRules: 'StartHalfSetplayRules' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { HalfStartSetplayHandler: 2, ShootoutSetplayHandler: 0, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IStartHalfSetplayRules DefaultHalfStartSetplayRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChoreoEnabledSetplayHandlersData: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint ChoreoEnabledSetplayHandlersData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnOutOfPlay: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool ResetOnOutOfPlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
