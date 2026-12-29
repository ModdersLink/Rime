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
	/// BtreeSettings, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBtreeSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Realm: 'BTreeRealm' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		BTreeRealm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EstimatedDeferredActions: 'UInt32' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 16 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		uint EstimatedDeferredActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunAgentsOnJobs: 'Boolean' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool RunAgentsOnJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JobsPerThreadLimitCount: 'Int32' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		int JobsPerThreadLimitCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JobsPerThreadLimitEnabled: 'Boolean' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool JobsPerThreadLimitEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
