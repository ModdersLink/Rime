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
	/// GameEventsListElementData, declared in Casablanca, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Whiteshark.<br/>
	/// </remarks>
	public interface IGameEventsListElementData :
		IBFUIElementEntityData,
		IWSUIElementEntityData
	{
		/// <summary>
		/// The type of GameEventsListElementData.Blueprints, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBFUIWidgetBlueprint?&gt;: 'BFUIWidgetBlueprint[]' from Casablanca.<br/>
		/// IList&lt;IUIWidgetBlueprint?&gt;: 'UIWidgetBlueprint[]' from Whiteshark.<br/>
		/// </remarks>
		public union BlueprintsUnion(IList<IBFUIWidgetBlueprint?>, IList<IUIWidgetBlueprint?>);

		/// <remarks>
		/// Blueprints: 'BFUIWidgetBlueprint[]' in Casablanca, 'UIWidgetBlueprint[]' in Whiteshark.<br/>
		/// Flags: none in Casablanca, Whiteshark.<br/>
		/// </remarks>
		BlueprintsUnion Blueprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rows: 'Int32' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Whiteshark.<br/>
		/// </remarks>
		int Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowTimeToLive: 'Float32' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Whiteshark.<br/>
		/// </remarks>
		float RowTimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryStrategy: 'GameEventsListEntryStrategy' in Casablanca, Whiteshark.<br/>
		/// Flags: none in Casablanca, Whiteshark.<br/>
		/// </remarks>
		IGameEventsListEntryStrategy? EntryStrategy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Origin: 'GameEventsListOrigin' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Whiteshark.<br/>
		/// </remarks>
		GameEventsListOrigin Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushOldElements: 'Boolean' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: true in Casablanca, Whiteshark.<br/>
		/// </remarks>
		bool PushOldElements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OldToNew: 'Boolean' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: true in Casablanca, Whiteshark.<br/>
		/// </remarks>
		bool OldToNew
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseStencil: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool UseStencil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
