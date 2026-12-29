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
	/// ConditionValueNodeConfigData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IConditionValueNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// Conditions: 'ConditionValueGroupConfig[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IConditionValueGroupConfig> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
