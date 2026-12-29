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
	/// StartGameArgs, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IStartGameArgs
	{
		/// <remarks>
		/// GameArguments: 'CString' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		string GameArguments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ids: 'CrossLaunchIds' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: { XboxOneId: "", Ps4NAId: "", Ps4EUId: "", Ps4JPId: "", MasterTitleId: "", MultiplayerId: "" } in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		ICrossLaunchIds Ids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaunchX86Version: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool LaunchX86Version
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
