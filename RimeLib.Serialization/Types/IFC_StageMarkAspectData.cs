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
	/// FC_StageMarkAspectData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFC_StageMarkAspectData :
		IFC_ConversationAspectData
	{
		/// <remarks>
		/// ConversationAction: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier ConversationAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForAdd: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList WaitForAdd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForRemoval: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList WaitForRemoval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
