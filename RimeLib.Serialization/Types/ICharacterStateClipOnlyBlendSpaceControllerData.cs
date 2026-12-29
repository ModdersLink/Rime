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
	/// CharacterStateClipOnlyBlendSpaceControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateClipOnlyBlendSpaceControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateClipOnlyBlendSpaceControllerData.ClipMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// BlendSpaceClipMode: 'BlendSpaceClipMode' from Casablanca, Incom, Walrus.<br/>
		/// MMBlendSpaceClipMode: 'MMBlendSpaceClipMode' from Kingston.<br/>
		/// </remarks>
		public union ClipModeUnion(BlendSpaceClipMode, MMBlendSpaceClipMode);

		/// <summary>
		/// The type of CharacterStateClipOnlyBlendSpaceControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IFloatChannelData?&gt;: 'FloatChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicFloatChannelRef&gt;: 'PublicFloatChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IFloatChannelData?>, IList<IPublicFloatChannelRef>);

		/// <remarks>
		/// VoronoiDiagram: 'VoronoiDiagram' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { PosMin: { x: 0.0, y: 0.0 }, PosMax: { x: 0.0, y: 0.0 }, PosCentroid: { x: 0.0, y: 0.0 }, Items: null, Triangles: null, Edges: null, GridItems: null, XGridStep: 0.0, YGridStep: 0.0, Rows: 0, Columns: 0 } in Casablanca, { Items: null, Triangles: null, Edges: null, GridItems: null, PosMin: { x: 0.0, y: 0.0 }, PosMax: { x: 0.0, y: 0.0 }, PosCentroid: { x: 0.0, y: 0.0 }, XGridStep: 0.0, YGridStep: 0.0, Rows: 0, Columns: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IVoronoiDiagram VoronoiDiagram
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipMode: 'BlendSpaceClipMode' in Casablanca, Incom, Walrus, 'MMBlendSpaceClipMode' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ClipModeUnion ClipMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'FloatChannelData[]' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDiff: 'Vec2[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IVec2> MaxDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MMVoronoiDiagram: 'MMVoronoiDiagram' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Triangles: null, Edges: null, Items: null, GridItems: null, PosMin: { X: 0.0, Y: 0.0 }, PosMax: { X: 0.0, Y: 0.0 }, PosCentroid: { X: 0.0, Y: 0.0 }, Rows: 0, YGridStep: 0.0, Columns: 0, XGridStep: 0.0 } in Kingston.<br/>
		/// </remarks>
		IMMVoronoiDiagram MMVoronoiDiagram
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wrap: 'Boolean[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<bool> Wrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clamp: 'Vec2[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IVec2> Clamp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
