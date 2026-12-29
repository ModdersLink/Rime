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
	/// AIVehicleBehaviourData, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAIVehicleBehaviourData :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controls: 'CString[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<string> Controls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behaviours: 'CString[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<string> Behaviours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Goals: 'CString[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<string> Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intents: 'IntentData[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<IIntentData> Intents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
