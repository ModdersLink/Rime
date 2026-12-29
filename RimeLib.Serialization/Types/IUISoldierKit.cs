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
	/// UISoldierKit, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IUISoldierKit :
		IDataContainer
	{
		/// <remarks>
		/// KitTagData: 'BFUIKitSelectionTagsData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TagsCollection: null, CurrentTeamOnly: false } in Glacier.<br/>
		/// </remarks>
		IBFUIKitSelectionTagsData KitTagData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UISoldierLoadouts: 'UISoldierLoadout[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IUISoldierLoadout?> UISoldierLoadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'SoldierKitId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Id: 0 } in Glacier.<br/>
		/// </remarks>
		ISoldierKitId Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint KitId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDisabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
