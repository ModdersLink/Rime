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
	/// StarshipCinebitDirectorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipCinebitDirectorData :
		ICinebitDirectorData
	{
		/// <remarks>
		/// ToPilotModeTransition: 'CinebitTransitionData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitTransitionData? ToPilotModeTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PilotMode: 'CinebitModeData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitModeData? PilotMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookMode: 'CinebitModeData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitModeData? FreeLookMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookInputActivate: 'CinebitInputData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInputData? FreeLookInputActivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookInputDeactivate: 'CinebitInputData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInputData? FreeLookInputDeactivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomModes: 'StarshipCinebitDirectorCustomModeData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipCinebitDirectorCustomModeData?> CustomModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookInputMap: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "IncomStarshipInputConcepts" in Incom.<br/>
		/// </remarks>
		string FreeLookInputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
