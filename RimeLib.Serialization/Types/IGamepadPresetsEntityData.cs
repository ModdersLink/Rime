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
	/// GamepadPresetsEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IGamepadPresetsEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of GamepadPresetsEntityData.ActionMaps, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IInputActionMapsData?&gt;: 'InputActionMapsData[]' from Excalibur, Roboto.<br/>
		/// IList&lt;IEntryInputActionMapsData?&gt;: 'EntryInputActionMapsData[]' from Genesis.<br/>
		/// </remarks>
		public union ActionMapsUnion(IList<IInputActionMapsData?>, IList<IEntryInputActionMapsData?>);

		/// <remarks>
		/// ActionMaps: 'InputActionMapsData[]' in Excalibur, Roboto, 'EntryInputActionMapsData[]' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		ActionMapsUnion ActionMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMapId: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string DefaultMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedDeviceType: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 2 in Genesis.<br/>
		/// </remarks>
		int SelectedDeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
