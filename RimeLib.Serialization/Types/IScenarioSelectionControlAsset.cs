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
	/// ScenarioSelectionControlAsset, declared in Dingo, Dingo_1.0.32.5, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Madden26.<br/>
	/// </remarks>
	public interface IScenarioSelectionControlAsset :
		IAntAsset
	{
		/// <summary>
		/// The type of ScenarioSelectionControlAsset.IgnorableRegistryFields, which differs between games.
		/// </summary>
		/// <remarks>
		/// ScenarioQryRegFieldFlags: 'ScenarioQryRegFieldFlags' from Dingo, Dingo_1.0.32.5.<br/>
		/// Void: 'Void' from Madden26.<br/>
		/// </remarks>
		public union IgnorableRegistryFieldsUnion(ScenarioQryRegFieldFlags, Void);

		/// <remarks>
		/// IgnorableGameStateFieldAssets: 'ValueAsset[]' in Dingo, Dingo_1.0.32.5, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden26.<br/>
		/// </remarks>
		IList<IValueAsset?> IgnorableGameStateFieldAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorableRegistryFields: 'ScenarioQryRegFieldFlags' in Dingo, Dingo_1.0.32.5, 'Void' in Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, none in Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IgnorableRegistryFieldsUnion IgnorableRegistryFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
