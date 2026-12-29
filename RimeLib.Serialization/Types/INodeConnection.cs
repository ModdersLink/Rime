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
	/// NodeConnection, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface INodeConnection :
		IDataContainer
	{
		/// <remarks>
		/// AnchorPoints: 'Vec2[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IVec2> AnchorPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceNode: 'Node' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INode? SourceNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestPortName: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string DestPortName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePortName: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string SourcePortName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestNode: 'Node' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INode? DestNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceMember: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string SourceMember
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestMember: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string DestMember
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
