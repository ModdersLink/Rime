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
	/// AINavigationTeamDataAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAINavigationTeamDataAsset :
		IAsset
	{
		/// <remarks>
		/// TeamPathSpecListOverrides: 'AITeamPathSpecListOverride[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAITeamPathSpecListOverride> TeamPathSpecListOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamPathSpecListDefault: 'AITeamPathSpecList' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TeamPathSpecs: null } in Glacier.<br/>
		/// </remarks>
		IAITeamPathSpecList TeamPathSpecListDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamPathSpecList: 'AITeamPathSpec[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAITeamPathSpec> TeamPathSpecList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
