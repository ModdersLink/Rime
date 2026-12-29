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
	/// PamCreatureLocoMotorComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamCreatureLocoMotorComponentData :
		ICreatureLocoMotorComponentData
	{
		/// <remarks>
		/// AdditionalAntBindings: 'PamLocoBindings' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamLocoBindings? AdditionalAntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PamCLAntBindings: 'PamCreatureLocoBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntGoalPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCreatureLocoBinding PamCLAntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
